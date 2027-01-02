class Solution {
    public int[] findNumbers(int[] nums) {
        TreeSet<Integer> found = new TreeSet<>();  // holds each number once, in increasing order
        for (int n : nums) {
            String digits = String.valueOf(n);
            String missing = "";
            for (char d : new char[] {'1', '2', '3'}) {
                if (digits.indexOf(d) < 0) missing += d;
            }
            if (missing.isEmpty()) {
                found.add(n);
            }
        }
        int[] answer = found.stream().mapToInt(Integer::intValue).toArray();
        return answer;
    }
}
