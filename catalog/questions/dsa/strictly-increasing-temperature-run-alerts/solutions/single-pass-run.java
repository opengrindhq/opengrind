class Solution {
    public int[] strictRunAlerts(int[] temps) {
        List<Integer> alerts = new ArrayList<>();
        int run = 1;
        for (int i = 1; i < temps.length; i++) {
            if (temps[i] > temps[i - 1]) run++;
            else run = 1;
            if (run >= 5) alerts.add(i);
        }
        return alerts.stream().mapToInt(Integer::intValue).toArray();
    }
}
