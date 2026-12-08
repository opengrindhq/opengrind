-- A ban must reach the Publisher: it reads users by updated_at, and a hand-made `UPDATE users SET banned = 1` doesn't touch it.
CREATE TRIGGER users_ban_touches AFTER UPDATE OF banned ON users
BEGIN
  UPDATE users SET updated_at = datetime('now') WHERE id = NEW.id;
END;
-- A person's taps today, so a few accounts can't use up the day's rows written. Counted in the same batch as the tap: 4 rows a tap in all.
ALTER TABLE users ADD COLUMN tap_day TEXT;
ALTER TABLE users ADD COLUMN tap_n INTEGER NOT NULL DEFAULT 0;
