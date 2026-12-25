class Solution {
    public boolean hasAllCodes(String s, int k) {
        int total = 1 << k;
        int last = s.length() - k;
        Set<String> windows = new HashSet<>();
        for (int i = 0; i <= last; i++) {
            String window = s.substring(i, i + k);
            windows.add(window);
        }
        return windows.size() == total;
    }
}
