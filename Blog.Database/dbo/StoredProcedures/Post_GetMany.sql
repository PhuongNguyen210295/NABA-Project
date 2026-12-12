CREATE PROCEDURE [dbo].[Post_GetMany]
AS
begin
	set nocount on
	select PostId, Title, Content, UserId, Created
	from dbo.Phuong_Posts
	order by Created
end
