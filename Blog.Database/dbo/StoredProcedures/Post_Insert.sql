CREATE PROCEDURE [dbo].[Post_Insert]
	@Title nvarchar(256),
	@Content nvarchar(MAX),
	@UserId nvarchar(128)
AS
begin
	set nocount on
	insert into dbo.Phuong_Posts(Title, Content, UserId)
	values(@Title, @Content, @UserId)
	select cast(SCOPE_IDENTITY() as int) as PostId
end
