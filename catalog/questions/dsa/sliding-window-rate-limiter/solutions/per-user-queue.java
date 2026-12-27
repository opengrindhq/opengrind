class Solution {
    public boolean[] allowRequests(int[] userIds, int[] times, int limit, int window) {
        Map<Integer, Deque<Integer>> history = new HashMap<>();
        Set<Integer> refused = new HashSet<>();
        boolean[] answers = new boolean[userIds.length];
        for (int i = 0; i < userIds.length; i++) {
            int user = userIds[i];
            int now = times[i];
            int start = now - window;  // times at start or before are too old
            if (refused.contains(user)) {
                answers[i] = false;
                continue;
            }
            Deque<Integer> recent = history.computeIfAbsent(user, k -> new ArrayDeque<>());
            while (!recent.isEmpty() && recent.peekFirst() <= start) {
                recent.pollFirst();
            }
            recent.addLast(now);
            int count = recent.size();
            boolean allowed = count <= limit;
            if (!allowed) {
                refused.add(user);
            }
            answers[i] = allowed;
        }
        return answers;
    }
}
