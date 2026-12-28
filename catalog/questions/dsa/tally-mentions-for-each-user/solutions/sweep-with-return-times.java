class Solution {
    public int[] countMentions(int numberOfUsers, String[][] events) {
        int[] mentions = new int[numberOfUsers];
        // A user is online at any time from their return time on; 0 means they never went offline.
        int[] backOnlineAt = new int[numberOfUsers];
        String[][] ordered = events.clone();
        // A status change at a time is applied before any message at that time.
        Arrays.sort(ordered, (a, b) -> {
            int timeA = Integer.parseInt(a[1]), timeB = Integer.parseInt(b[1]);
            if (timeA != timeB) return Integer.compare(timeA, timeB);
            return Boolean.compare(!a[0].equals("OFFLINE"), !b[0].equals("OFFLINE"));
        });
        for (String[] event : ordered) {
            int now = Integer.parseInt(event[1]);
            String payload = event[2];
            if (event[0].equals("OFFLINE")) {
                int user = Integer.parseInt(payload);
                backOnlineAt[user] = now + 60;
            } else if (payload.equals("ALL")) {
                for (int user = 0; user < numberOfUsers; user++) mentions[user]++;
            } else if (payload.equals("HERE")) {
                for (int user = 0; user < numberOfUsers; user++) {
                    if (backOnlineAt[user] <= now) mentions[user]++;
                }
            } else {
                for (String token : payload.split(" ")) {
                    mentions[Integer.parseInt(token.substring(2))]++;
                }
            }
        }
        return mentions;
    }
}
