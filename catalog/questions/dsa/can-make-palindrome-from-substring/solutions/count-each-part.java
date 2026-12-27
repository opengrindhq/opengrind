class Solution {
    public List<Boolean> canMakePaliQueries(String s, int[][] queries) {
        List<Boolean> answer = new ArrayList<>();
        for (int[] query : queries) {
            int left = query[0], right = query[1], k = query[2];
            int[] counts = new int[26];
            for (int i = left; i <= right; i++) counts[s.charAt(i) - 'a']++;
            int odd = 0;
            for (int count : counts) odd += count % 2;
            int changes = odd / 2;
            answer.add(changes <= k);
        }
        return answer;
    }
}
