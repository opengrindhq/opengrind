class Solution {
    public int[] goodDaysToRobBank(int[] security, int time) {
        int n = security.length;
        int[] falling = new int[n];
        int[] rising = new int[n];
        // falling[i]: how many steps ending at day i never rise.
        for (int i = 1; i < n; i++) {
            if (security[i - 1] >= security[i]) falling[i] = falling[i - 1] + 1;
        }
        // rising[i]: how many steps starting at day i never fall.
        for (int i = n - 2; i >= 0; i--) {
            if (security[i] <= security[i + 1]) rising[i] = rising[i + 1] + 1;
        }
        List<Integer> days = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (falling[i] >= time && rising[i] >= time) days.add(i);
        }
        int[] answer = new int[days.size()];
        for (int k = 0; k < answer.length; k++) {
            answer[k] = days.get(k);
        }
        return answer;
    }
}
