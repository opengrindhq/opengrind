class Solution {
    public int countOccurrences(String parent, String sub) {
        int m = sub.length();
        int last = parent.length() - m; // the last start that leaves room for sub
        int count = 0;
        for (int start = 0; start <= last; start++) {
            int k = 0;
            while (k < m && Character.toLowerCase(parent.charAt(start + k)) == Character.toLowerCase(sub.charAt(k))) k++;
            if (k == m) count++;
        }
        return count;
    }
}
