class Solution {
    public boolean[] allowRequests(int[] userIds, int[] times, int limit, int window) {
        boolean[] answers = new boolean[userIds.length];
        for (int i = 0; i < userIds.length; i++) {
            int user = userIds[i];
            int now = times[i];
            int start = now - window;  // times at start or before are too old
            int count = 0;
            boolean refused = false;
            for (int j = 0; j <= i; j++) {
                if (userIds[j] != user) {
                    continue;
                }
                if (times[j] > start) {
                    count++;
                }
                if (j < i && !answers[j]) {
                    refused = true;
                }
            }
            boolean allowed = count <= limit && !refused;
            answers[i] = allowed;
        }
        return answers;
    }
}
