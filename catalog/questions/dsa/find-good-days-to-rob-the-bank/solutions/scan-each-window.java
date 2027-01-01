class Solution {
    public int[] goodDaysToRobBank(int[] security, int time) {
        int n = security.length;
        List<Integer> days = new ArrayList<>();
        for (int i = time; i < n - time; i++) {
            // Going back from day i: how many steps never rise, up to time of them.
            int before = 0;
            while (before < time && security[i - before - 1] >= security[i - before]) before++;
            // Going on from day i: how many steps never fall, up to time of them.
            int after = 0;
            while (after < time && security[i + after] <= security[i + after + 1]) after++;
            if (before == time && after == time) days.add(i);
        }
        int[] answer = new int[days.size()];
        for (int k = 0; k < answer.length; k++) {
            answer[k] = days.get(k);
        }
        return answer;
    }
}
