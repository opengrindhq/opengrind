class Solution {
    public int sparseSearch(String[] words, String target) {
        int lo = 0, hi = words.length - 1;
        while (lo <= hi) {
            int mid = lo + (hi - lo) / 2;
            int m = mid;
            while (m >= lo && words[m].isEmpty()) m--;
            if (m < lo) {
                lo = mid + 1;
                continue;
            }
            if (words[m].equals(target)) return m;
            if (words[m].compareTo(target) < 0) lo = mid + 1;
            else hi = m - 1;
        }
        return -1;
    }
}
