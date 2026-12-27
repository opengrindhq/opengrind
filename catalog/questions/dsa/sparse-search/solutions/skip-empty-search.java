class Solution {
    public int sparseSearch(String[] words, String target) {
        int lo = 0, hi = words.length - 1;
        while (lo <= hi) {
            int mid = lo + (hi - lo) / 2;
            int near = mid;
            // Step back to the nearest word, but never past lo.
            while (near >= lo && words[near].isEmpty()) near--;
            if (near < lo) {
                lo = mid + 1;  // no word between lo and mid
                continue;
            }
            String word = words[near];
            if (word.equals(target)) return near;
            if (word.compareTo(target) < 0) lo = mid + 1;
            else hi = near - 1;
        }
        return -1;
    }
}
