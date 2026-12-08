class Solution {
    public int[] beautifulIndices(String s, String a, String b, int k) {
        List<Integer> startsA = findAll(s, a);
        List<Integer> startsB = findAll(s, b);
        List<Integer> result = new ArrayList<>();
        int lo = 0;
        for (int i : startsA) {
            while (lo < startsB.size() && startsB.get(lo) < i - k) {
                lo++;
            }
            if (lo < startsB.size() && startsB.get(lo) <= i + k) {
                result.add(i);
            }
        }
        int[] out = new int[result.size()];
        for (int t = 0; t < out.length; t++) {
            out[t] = result.get(t);
        }
        return out;
    }

    private static List<Integer> findAll(String text, String pat) {
        int m = pat.length();
        int[] pi = new int[m];
        for (int q = 1, k = 0; q < m; q++) {
            while (k > 0 && pat.charAt(q) != pat.charAt(k)) k = pi[k - 1];
            if (pat.charAt(q) == pat.charAt(k)) k++;
            pi[q] = k;
        }
        List<Integer> found = new ArrayList<>();
        int k = 0;
        for (int pos = 0; pos < text.length(); pos++) {
            char ch = text.charAt(pos);
            while (k > 0 && ch != pat.charAt(k)) k = pi[k - 1];
            if (ch == pat.charAt(k)) k++;
            if (k == m) {
                found.add(pos - m + 1);
                k = pi[k - 1];
            }
        }
        return found;
    }
}
