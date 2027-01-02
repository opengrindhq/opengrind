class Solution {
    public String smallestString(String s) {
        String best = null;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            String here = null; // the smallest string from a run that starts here
            for (int stop = start; stop < n; stop++) {
                char[] chars = s.toCharArray();
                for (int k = start; k <= stop; k++) {
                    chars[k] = chars[k] == 'a' ? 'z' : (char) (chars[k] - 1);
                }
                String candidate = new String(chars);
                if (here == null || candidate.compareTo(here) < 0) here = candidate;
            }
            if (best == null || here.compareTo(best) < 0) best = here;
        }
        return best;
    }
}
