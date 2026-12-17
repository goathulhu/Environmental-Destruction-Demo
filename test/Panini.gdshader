shader_type canvas_item;

uniform sampler2D screen_texture;

uniform float strength : hint_range(0.0, 2.0) = 0.2;

uniform float zoom : hint_range(0.1, 2.0) = 1.174;

// s0.0 - z1.0
// s0.1 - z1.095
// s0.2 - z1.174
// s0.25 - z1.208
// s0.3 - z1.24
// s0.4 - z1.298
// s0.5 - z1.347

// s1.0 - z1.52
// s2.0 - z1.694

void fragment() {
	vec2 texture_size = vec2(textureSize(screen_texture, 0));
	vec2 extent = vec2(texture_size.x / texture_size.y, 1.0);
	vec2 view_pos = (UV * 2.0 - 1.0) * extent / zoom;
	
	float plane_distance = 1.0 + strength;
	float ray_length_sq = view_pos.x * view_pos.x + plane_distance * plane_distance;
	
	float x_d = view_pos.x * strength;
	float discriminant = ray_length_sq - x_d * x_d;
	
	float hit_z = (-x_d * view_pos.x + plane_distance * sqrt(discriminant)) / ray_length_sq;
	float hit_depth = hit_z + strength;

	vec2 hit_pos = view_pos * (hit_depth / plane_distance);
	vec2 projected = hit_pos / hit_z;
	
	//COLOR = texture(screen_texture, projected / extent * 0.5 + 0.5);
	
	// edge test thingy
	vec2 uv = projected / extent * 0.5 + 0.5;
	if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) COLOR = vec4(0.0);
	else COLOR = texture(screen_texture, uv);
}
