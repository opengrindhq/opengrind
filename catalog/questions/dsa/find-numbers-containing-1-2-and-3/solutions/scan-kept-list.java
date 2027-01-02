class Solution {
    public int[] findNumbers(int[] nums) {
        List<Integer> kept = new ArrayList<>();
        for (int n : nums) {
            String digits = String.valueOf(n);
            String missing = "";
            for (char d : new char[] {'1', '2', '3'}) {
                if (digits.indexOf(d) < 0) missing += d;
            }
            if (missing.isEmpty()) {
                int at = 0;
                while (at < kept.size() && kept.get(at) != n) at++;
                if (at == kept.size()) kept.add(n);
            }
        }
        int[] answer = new int[kept.size()];
        for (int i = 0; i < answer.length; i++) answer[i] = kept.get(i);
        Arrays.sort(answer);
        return answer;
    }
}
