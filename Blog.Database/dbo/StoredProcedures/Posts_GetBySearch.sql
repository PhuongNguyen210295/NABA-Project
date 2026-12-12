CREATE PROCEDURE [dbo].[Posts_GetBySearch]
	@Search nvarchar(256)
AS
begin
	set nocount on
	-- Escape LIKE wildcards so a search for "50%" or "a_b" matches literally.
	declare @Pattern nvarchar(600) =
		'%' + replace(replace(replace(@Search, '[', '[[]'), '%', '[%]'), '_', '[_]') + '%'
	select PostId, Title, Content, UserId, Created
	from dbo.Phuong_Posts
	where Title like @Pattern
	order by Created
end
