class Solution {
    public int[] findingUsersActiveMinutes(int[][] logs, int k) {
        Map<Integer, Set<Integer>> minutes = new HashMap<>();
        for (int[] action : logs) {
            minutes.computeIfAbsent(action[0], id -> new HashSet<>()).add(action[1]);
        }
        int[] answer = new int[k];
        for (Set<Integer> seen : minutes.values()) {
            // The first item of the answer counts users with exactly 1 active minute.
            answer[seen.size() - 1]++;
        }
        return answer;
    }
}
