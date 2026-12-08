class Solution {
    public int maxPotholesFixed(String road, int budget) {
        List<Integer> runs = new ArrayList<>();
        int cur = 0;
        for (char c : road.toCharArray()) {
            if (c == 'x') {
                cur++;
            } else {
                if (cur > 0) runs.add(cur);
                cur = 0;
            }
        }
        if (cur > 0) runs.add(cur);
        runs.sort(Collections.reverseOrder());
        int total = 0, left = budget;
        for (int length : runs) {
            if (left >= length + 1) {
                total += length;
                left -= length + 1;
            } else {
                if (left >= 2) total += left - 1;
                break;
            }
        }
        return total;
    }
}
