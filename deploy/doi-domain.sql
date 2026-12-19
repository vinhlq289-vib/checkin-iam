-- Đổi domain trong database checkin_iam đã seed (seed chỉ thêm cái còn thiếu, không ghi đè).
-- Database mới, chưa seed lần nào thì không cần chạy. Chạy lại nhiều lần không sao.
--   docker exec -i checkin-postgres-production psql -U postgres -d checkin_iam -v ON_ERROR_STOP=1 -1 -f - < deploy/doi-domain.sql
CREATE TEMP TABLE doi_domain (cu text, moi text);
INSERT INTO doi_domain VALUES
  ('https://id-phuongandong.vinbill.vn',       'https://id.phuongandong-vpdu.vn'),
  ('https://id-admin-phuongandong.vinbill.vn', 'https://id-admin.phuongandong-vpdu.vn'),
  ('https://iam-admin-api.example.vn',         'https://id-admin-api.phuongandong-vpdu.vn'),
  ('https://phuongandong-vpdu-api.vinbill.vn', 'https://admin-api.phuongandong-vpdu.vn'),
  ('https://phuongandong-vpdu.vinbill.vn',     'https://phuongandong-vpdu.vn');

UPDATE "Clients" SET "ClientUri" = replace("ClientUri", cu, moi) FROM doi_domain WHERE starts_with("ClientUri", cu);
UPDATE "Clients" SET "FrontChannelLogoutUri" = replace("FrontChannelLogoutUri", cu, moi) FROM doi_domain WHERE starts_with("FrontChannelLogoutUri", cu);
UPDATE "ClientRedirectUris" SET "RedirectUri" = replace("RedirectUri", cu, moi) FROM doi_domain WHERE starts_with("RedirectUri", cu);
UPDATE "ClientPostLogoutRedirectUris" SET "PostLogoutRedirectUri" = replace("PostLogoutRedirectUri", cu, moi) FROM doi_domain WHERE starts_with("PostLogoutRedirectUri", cu);
UPDATE "ClientCorsOrigins" SET "Origin" = replace("Origin", cu, moi) FROM doi_domain WHERE starts_with("Origin", cu);
DROP TABLE doi_domain;
