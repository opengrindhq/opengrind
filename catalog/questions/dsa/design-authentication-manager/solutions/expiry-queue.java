import java.util.ArrayDeque;
import java.util.HashMap;
import java.util.Map;

class AuthenticationManager {
    private static class Entry {
        final String token;
        final int expires;

        Entry(String token, int expires) {
            this.token = token;
            this.expires = expires;
        }
    }

    private final int timeToLive;
    // Token id -> expiry time, for tokens still in the store.
    private final Map<String, Integer> expiry = new HashMap<>();
    // Entries in the order their expiries were set; the front expires first.
    private final ArrayDeque<Entry> order = new ArrayDeque<>();

    public AuthenticationManager(int timeToLive) {
        this.timeToLive = timeToLive;
    }

    private void remember(String tokenId, int currentTime) {
        int expires = currentTime + timeToLive;
        expiry.put(tokenId, expires);
        order.addLast(new Entry(tokenId, expires));
    }

    private void purge(int currentTime) {
        while (!order.isEmpty() && order.peekFirst().expires <= currentTime) {
            Entry front = order.pollFirst();
            String token = front.token;
            int ended = front.expires;
            // An entry left over from an earlier renewal no longer matches the map, so it is skipped.
            if (expiry.containsKey(token) && expiry.get(token) == ended) {
                expiry.remove(token);
            }
        }
    }

    public void generate(String tokenId, int currentTime) {
        remember(tokenId, currentTime);
    }

    public void renew(String tokenId, int currentTime) {
        purge(currentTime);
        if (expiry.containsKey(tokenId)) remember(tokenId, currentTime);
    }

    public int countUnexpiredTokens(int currentTime) {
        purge(currentTime);
        return expiry.size();
    }
}
