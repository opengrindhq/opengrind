class Solution {
    public int minMaxSpread(int[] photos, int k) {
        int[] a = photos.clone();
        Arrays.sort(a);
        int n = a.length;
        int low = 0, high = a[n - 1] - a[0];
        while (low < high) {
            int mid = low + (high - low) / 2;
            int[] ok = starts(a, k, mid);
            if (ok[n] == 1) high = mid;
            else low = mid + 1;
        }
        return low;
    }

    private int[] starts(int[] a, int k, int limit) {
        int n = a.length;
        // ok[j] is 1 when a group can start at photo j: the photos before it split into groups within the limit.
        int[] ok = new int[n + 1];
        ok[0] = 1;
        // prefix[j] counts the 1s before place j.
        int[] prefix = new int[n + 2];
        prefix[1] = 1;
        int lo = 0; // the farthest back a group can start and stay within the limit
        for (int i = 1; i <= n; i++) {
            int newest = a[i - 1]; // the last photo of the group
            int last = i - k; // the latest start that leaves k photos in the group
            int good = 0;
            while (newest - a[lo] > limit) lo++;
            if (lo <= last) {
                int upto = prefix[last + 1];
                int before = prefix[lo];
                good = upto - before;
            }
            ok[i] = good > 0 ? 1 : 0;
            prefix[i + 1] = prefix[i] + ok[i];
        }
        return ok;
    }
}
