class Solution {
    public String largestNumber(int[] nums) {
        List<String> parts = new ArrayList<>();
        for (int n : nums) parts.add(String.valueOf(n));
        StringBuilder joined = new StringBuilder();
        while (!parts.isEmpty()) {
            int best = 0;
            for (int i = 1; i < parts.size(); i++) {
                String a = parts.get(i), b = parts.get(best);
                String ab = a + b, ba = b + a; // same length, so the bigger text is the bigger number
                if (ab.compareTo(ba) > 0) best = i;
            }
            joined.append(parts.remove(best));
        }
        return joined.charAt(0) == '0' ? "0" : joined.toString();
    }
}
