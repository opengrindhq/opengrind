class Solution {
    public int minAdditions(String s) {
        List<Integer> lengths = new ArrayList<>();
        int i = 0;
        while (i < s.length()) {
            int j = i;
            while (j < s.length() && s.charAt(j) == s.charAt(i)) j++;
            lengths.add(j - i);
            i = j;
        }
        long best = -1;
        for (int target = 1; target <= s.length(); target++) {
            long total = 0;
            boolean fits = true;
            for (int length : lengths) {
                if (length > target) {
                    // A block can't shrink, so this length is out of reach.
                    fits = false;
                    break;
                }
                total += target - length;
            }
            if (fits && (best == -1 || total < best)) best = total;
        }
        return (int) best;
    }
}
