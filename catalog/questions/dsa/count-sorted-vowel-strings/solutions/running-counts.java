class Solution {
    public int countVowelStrings(int n) {
        int[] counts = {1, 1, 1, 1, 1};
        for (int step = 1; step < n; step++) {
            int total = 0;
            for (int v = 0; v < 5; v++) {
                total += counts[v];
                counts[v] = total;
            }
        }
        int answer = 0;
        for (int c : counts) answer += c;
        return answer;
    }
}
