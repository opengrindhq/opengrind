class Solution {
    public String[] findRelativeRanks(int[] score) {
        int n = score.length;
        // Each athlete's index goes with the score, so the labels can be written back to the right entry.
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> score[b] - score[a]);
        String[] medals = {"Gold Medal", "Silver Medal", "Bronze Medal"};
        String[] answer = new String[n];
        for (int place = 1; place <= n; place++) {
            int i = order[place - 1];
            answer[i] = place <= 3 ? medals[place - 1] : String.valueOf(place);
        }
        return answer;
    }
}
