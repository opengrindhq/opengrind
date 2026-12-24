class Solution {
    public List<String> findRepeatedDnaSequences(String s) {
        int mask = (1 << 20) - 1;
        Set<Integer> seen = new HashSet<>();
        Map<Integer, String> repeated = new LinkedHashMap<>();
        int code = 0;
        for (int i = 0; i < s.length(); i++) {
            int bits = "ACGT".indexOf(s.charAt(i));
            code = ((code << 2) | bits) & mask;
            if (i >= 9) {
                int start = i - 9;
                if (seen.contains(code) && !repeated.containsKey(code)) {
                    repeated.put(code, s.substring(start, i + 1));
                }
                seen.add(code);
            }
        }
        return new ArrayList<>(repeated.values());
    }
}
