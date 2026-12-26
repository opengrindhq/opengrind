class Solution {
    public String mostBookedRoom(String[] events) {
        HashMap<String, Integer> counts = new HashMap<>();
        for (String event : events) {
            if (event.charAt(0) == '+') {
                String room = event.substring(1);
                counts.merge(room, 1, Integer::sum);
            }
        }
        String best = null;
        int bestCount = 0;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String room = entry.getKey();
            int count = entry.getValue();
            if (count > bestCount || (count == bestCount && room.compareTo(best) < 0)) {
                best = room;
                bestCount = count;
            }
        }
        return best;
    }
}
