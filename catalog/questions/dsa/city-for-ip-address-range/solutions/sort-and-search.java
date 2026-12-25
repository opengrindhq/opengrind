class Solution {
    public String findCity(List<List<String>> ranges, String ip) {
        int n = ranges.size();
        long[][] rows = new long[n][3];
        for (int i = 0; i < n; i++) {
            rows[i][0] = toNumber(ranges.get(i).get(0));
            rows[i][1] = toNumber(ranges.get(i).get(1));
            rows[i][2] = i;
        }
        Arrays.sort(rows, (a, b) -> Long.compare(a[0], b[0]));
        long target = toNumber(ip);
        // Find the last range that starts at or before the target.
        int low = 0, high = n - 1, found = -1;
        while (low <= high) {
            int mid = low + (high - low) / 2;
            if (rows[mid][0] <= target) {
                found = mid;
                low = mid + 1;
            } else {
                high = mid - 1;
            }
        }
        if (found >= 0 && target <= rows[found][1]) {
            return ranges.get((int) rows[found][2]).get(2);
        }
        return "";
    }

    private long toNumber(String address) {
        String[] parts = address.split("\\.");
        long value = 0;
        for (String part : parts) {
            value = value * 256 + Long.parseLong(part);
        }
        return value;
    }
}
