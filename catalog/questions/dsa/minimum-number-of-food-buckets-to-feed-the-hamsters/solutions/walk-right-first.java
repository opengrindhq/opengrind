class Solution {
    public int minimumBuckets(String hamsters) {
        int n = hamsters.length();
        boolean[] food = new boolean[n];
        int count = 0;
        for (int i = 0; i < n; i++) {
            if (hamsters.charAt(i) != 'H') continue;
            if ((i > 0 && food[i - 1]) || (i + 1 < n && food[i + 1])) continue;
            if (i + 1 < n && hamsters.charAt(i + 1) == '.') {
                food[i + 1] = true;
            } else if (i > 0 && hamsters.charAt(i - 1) == '.') {
                food[i - 1] = true;
            } else {
                return -1;
            }
            count++;
        }
        return count;
    }
}
