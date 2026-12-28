class Solution {
    public String splitLoopMax(String[] strings) {
        String best = "";
        int n = strings.length;
        for (int dir = 0; dir < 2; dir++) {
            String[] seq = new String[n];
            for (int k = 0; k < n; k++) seq[k] = dir == 0 ? strings[k] : strings[n - 1 - k];
            String[] pieces = new String[n];
            for (int k = 0; k < n; k++) pieces[k] = largerForm(seq[k]);
            for (int i = 0; i < n; i++) {
                StringBuilder mid = new StringBuilder();
                for (int k = 1; k < n; k++) mid.append(pieces[(i + k) % n]);
                String middle = mid.toString();
                String[] options = {seq[i], reversed(seq[i])};
                String top = "";  // the largest line with the cut in piece i
                for (String t : options) {
                    for (int j = 0; j <= t.length(); j++) {
                        String cand = t.substring(j) + middle + t.substring(0, j);
                        if (cand.compareTo(top) > 0) top = cand;
                    }
                }
                if (top.compareTo(best) > 0) best = top;
            }
        }
        return best;
    }

    private static String reversed(String s) {
        return new StringBuilder(s).reverse().toString();
    }

    private static String largerForm(String s) {
        String r = reversed(s);
        return s.compareTo(r) >= 0 ? s : r;
    }
}
