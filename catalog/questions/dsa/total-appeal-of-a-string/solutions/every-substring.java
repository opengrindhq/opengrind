class Solution {
    public long appealSum(String s) {
        long total = 0;
        for (int start = 0; start < s.length(); start++) {
            Set<Character> seen = new HashSet<>();
            for (int end = start; end < s.length(); end++) {
                seen.add(s.charAt(end));
                int appeal = seen.size();
                total += appeal;
            }
        }
        return total;
    }
}
