class Solution {
    public int[] beautifulIndices(String s, String a, String b, int k) {
        int n = s.length();
        final int FAR = 1000000000;
        int[] gap = new int[n];
        int last = -FAR;
        for (int j = 0; j < n; j++) {
            if (s.startsWith(b, j)) last = j;
            gap[j] = j - last;
        }
        int next = FAR;
        for (int j = n - 1; j >= 0; j--) {
            if (s.startsWith(b, j)) next = j;
            gap[j] = Math.min(gap[j], next - j);
        }
        List<Integer> found = new ArrayList<>();
        for (int i = 0; i + a.length() <= n; i++) {
            if (gap[i] <= k && s.startsWith(a, i)) found.add(i);
        }
        int[] answer = new int[found.size()];
        for (int t = 0; t < found.size(); t++) {
            answer[t] = found.get(t);
        }
        return answer;
    }
}
