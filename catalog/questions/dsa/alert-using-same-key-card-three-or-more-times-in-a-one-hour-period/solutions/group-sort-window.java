class Solution {
    public List<String> alertNames(String[] keyName, String[] keyTime) {
        Map<String, List<Integer>> uses = new TreeMap<>();
        for (int i = 0; i < keyName.length; i++) {
            int hours = Integer.parseInt(keyTime[i].substring(0, 2));
            int minutes = Integer.parseInt(keyTime[i].substring(3, 5));
            int minute = hours * 60 + minutes;
            uses.computeIfAbsent(keyName[i], k -> new ArrayList<>()).add(minute);
        }
        List<String> alerted = new ArrayList<>();
        for (Map.Entry<String, List<Integer>> entry : uses.entrySet()) {
            List<Integer> times = entry.getValue();
            Collections.sort(times);
            for (int i = 0; i + 2 < times.size(); i++) {
                int span = times.get(i + 2) - times.get(i);
                if (span <= 60) {
                    alerted.add(entry.getKey());
                    break;
                }
            }
        }
        return alerted;
    }
}
