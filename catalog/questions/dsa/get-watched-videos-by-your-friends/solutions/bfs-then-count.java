class Solution {
    public List<String> watchedVideosByFriends(List<List<String>> watchedVideos, int[][] friends, int id, int level) {
        int n = friends.length;
        int[] steps = new int[n];
        Arrays.fill(steps, -1);
        steps[id] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(id);
        while (!queue.isEmpty()) {
            int person = queue.poll();
            if (steps[person] == level) continue;
            for (int other : friends[person]) {
                if (steps[other] == -1) {
                    steps[other] = steps[person] + 1;
                    queue.add(other);
                }
            }
        }
        Map<String, Integer> counts = new HashMap<>();
        for (int person = 0; person < n; person++) {
            if (steps[person] != level) continue;
            for (String video : new HashSet<>(watchedVideos.get(person))) {
                counts.merge(video, 1, Integer::sum);
            }
        }
        List<String> answer = new ArrayList<>(counts.keySet());
        answer.sort(Comparator.comparingInt((String video) -> counts.get(video)).thenComparing(Comparator.naturalOrder()));
        return answer;
    }
}
