CREATE PROCEDURE [dbo].[User_GetMany]
AS
begin
	set nocount on
	select UserId, Name, Created
	from dbo.Phuong_User
	order by Created
end
