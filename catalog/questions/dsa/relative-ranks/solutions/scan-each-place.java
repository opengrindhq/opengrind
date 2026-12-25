class Solution {
    public String[] findRelativeRanks(int[] score) {
        int n = score.length;
        String[] medals = {"Gold Medal", "Silver Medal", "Bronze Medal"};
        List<Integer> remaining = new ArrayList<>(); // the athletes with no label yet
        for (int i = 0; i < n; i++) remaining.add(i);
        String[] answer = new String[n];
        for (int place = 1; place <= n; place++) {
            int at = 0; // where the best athlete sits in remaining
            for (int j = 1; j < remaining.size(); j++) {
                if (score[remaining.get(j)] > score[remaining.get(at)]) at = j;
            }
            int best = remaining.remove(at);
            answer[best] = place <= 3 ? medals[place - 1] : String.valueOf(place);
        }
        return answer;
    }
}
