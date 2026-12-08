SELECT g.handle, COUNT(DISTINCT f.watcher_id) AS watcher_count
FROM gardeners g
LEFT JOIN watches f ON f.watched_id = g.gardener_id AND f.watcher_id <> g.gardener_id
LEFT JOIN watches o ON o.watcher_id = g.gardener_id AND o.watched_id <> g.gardener_id
WHERE f.watcher_id IS NOT NULL OR o.watched_id IS NOT NULL
GROUP BY g.gardener_id, g.handle
ORDER BY g.handle;
