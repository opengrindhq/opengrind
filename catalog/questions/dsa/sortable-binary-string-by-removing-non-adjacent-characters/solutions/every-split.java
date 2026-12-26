class Solution {
    public boolean isSortable(String s) {
        int n = s.length();
        for (int p = 0; p <= n; p++) {
            List<Integer> removed = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((i < p && s.charAt(i) == '0') || (i >= p && s.charAt(i) == '1')) removed.add(i);
            }
            boolean works = true;
            for (int k = 0; k + 1 < removed.size(); k++) {
                if (removed.get(k + 1) - removed.get(k) == 1) works = false;
            }
            if (works) return true;
        }
        return false;
    }
}
