class Solution {
    public List<String> findHighAccessEmployees(List<List<String>> accessTimes) {
        Map<String, List<Integer>> minutesByName = new HashMap<>();
        for (List<String> entry : accessTimes) {
            String stamp = entry.get(1);
            int minutes = Integer.parseInt(stamp.substring(0, 2)) * 60 + Integer.parseInt(stamp.substring(2));
            minutesByName.computeIfAbsent(entry.get(0), k -> new ArrayList<>()).add(minutes);
        }
        List<String> high = new ArrayList<>();
        for (Map.Entry<String, List<Integer>> e : minutesByName.entrySet()) {
            List<Integer> times = e.getValue();
            Collections.sort(times);
            for (int i = 0; i + 2 < times.size(); i++) {
                if (times.get(i + 2) - times.get(i) < 60) {
                    high.add(e.getKey());
                    break;
                }
            }
        }
        return high;
    }
}
