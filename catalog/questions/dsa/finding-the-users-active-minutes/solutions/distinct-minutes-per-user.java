class Solution {
    public int[] findingUsersActiveMinutes(int[][] logs, int k) {
        Map<Integer, Set<Integer>> minutes = new HashMap<>();
        for (int[] action : logs) {
            int user = action[0], minute = action[1];
            Set<Integer> seen = minutes.computeIfAbsent(user, id -> new HashSet<>());
            seen.add(minute);
        }
        int[] answer = new int[k];
        for (Set<Integer> active : minutes.values()) {
            int count = active.size();
            // The first item, at index 0, counts users with exactly 1 active minute.
            int place = count - 1;
            answer[place] += 1;
        }
        return answer;
    }
}
