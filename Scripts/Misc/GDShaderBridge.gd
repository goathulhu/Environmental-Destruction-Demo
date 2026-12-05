extends Node

func SetBoolValue(Subject: GeometryInstance3D, Name: String, Value: bool):
	Subject.material_override.set_shader_parameter(Name, Value)

func SetIntValue(Subject: GeometryInstance3D, Name: String, Value: int):
	Subject.material_override.set_shader_parameter(Name, Value)

func SetFloatValue(Subject: GeometryInstance3D, Name: String, Value: float):
	Subject.material_override.set_shader_parameter(Name, Value)

func SetVector2Value(Subject: GeometryInstance3D, Name: String, Value: Vector2):
	Subject.material_override.set_shader_parameter(Name, Value)

func SetVector3Value(Subject: GeometryInstance3D, Name: String, Value: Vector3):
	Subject.material_override.set_shader_parameter(Name, Value)

func SetVector4Value(Subject: GeometryInstance3D, Name: String, Value: Vector4):
	Subject.material_override.set_shader_parameter(Name, Value)

func SetImageTextureValue(Subject: GeometryInstance3D, Name: String, Value: ImageTexture):
	Subject.material_override.set_shader_parameter(Name, Value)
