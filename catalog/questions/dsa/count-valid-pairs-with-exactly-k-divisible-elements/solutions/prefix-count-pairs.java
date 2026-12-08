class Solution {
    public int countValidPairs(int[] arr, int k, int x) {
        int top = 0;
        for (int v : arr) top = Math.max(top, v);
        int[] pref = new int[top + 1];
        for (int v : arr) if (v % x == 0) pref[v]++;
        for (int v = 1; v <= top; v++) pref[v] += pref[v - 1];
        int total = 0;
        int n = arr.length;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (arr[i] <= arr[j] && pref[arr[j]] - pref[arr[i] - 1] == k) total++;
        return total;
    }
}
