-- Votes and flags count only people who aren't banned, and a ban recounts the posts it touched. The counts live in posts.helpful and posts.flags.
DROP TRIGGER users_ban_touches;
CREATE TRIGGER users_ban_touches AFTER UPDATE OF banned ON users
BEGIN
  UPDATE users SET updated_at = datetime('now') WHERE id = NEW.id;
  UPDATE posts SET
    helpful = (SELECT COUNT(*) FROM votes v JOIN users u ON u.id = v.user_id WHERE v.post_id = posts.id AND v.status = 'live' AND u.banned = 0),
    flags = (SELECT COUNT(*) FROM post_flags f JOIN users u ON u.id = f.user_id WHERE f.post_id = posts.id AND u.banned = 0 AND f.created_at > COALESCE(posts.reviewed_at, '')),
    updated_at = datetime('now')
  WHERE id IN (SELECT post_id FROM votes WHERE user_id = NEW.id UNION SELECT post_id FROM post_flags WHERE user_id = NEW.id);
END;
-- A status changed by hand moves updated_at, so the Publisher's next read sees it.
CREATE TRIGGER posts_status_touches AFTER UPDATE OF status ON posts BEGIN UPDATE posts SET updated_at = datetime('now') WHERE id = NEW.id; END;
CREATE TRIGGER taps_status_touches AFTER UPDATE OF status ON taps BEGIN UPDATE taps SET updated_at = datetime('now') WHERE id = NEW.id; END;
CREATE TRIGGER votes_status_touches AFTER UPDATE OF status ON votes
BEGIN
  UPDATE votes SET updated_at = datetime('now') WHERE post_id = NEW.post_id AND user_id = NEW.user_id;
  UPDATE posts SET
    helpful = (SELECT COUNT(*) FROM votes v JOIN users u ON u.id = v.user_id WHERE v.post_id = posts.id AND v.status = 'live' AND u.banned = 0),
    updated_at = datetime('now')
  WHERE id = NEW.post_id;
END;
-- A person's votes today (changes of state, up to the cap).
ALTER TABLE users ADD COLUMN vote_day TEXT;
ALTER TABLE users ADD COLUMN vote_n INTEGER NOT NULL DEFAULT 0;
-- The review's check for a copied post reads the recent live ones. Only live rows are in this index, so it costs a row when a post goes live.
CREATE INDEX posts_live_recent ON posts(created_at) WHERE status = 'live';
