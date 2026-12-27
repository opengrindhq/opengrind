class Solution {
    public List<String> alertNames(String[] keyName, String[] keyTime) {
        int[] minutes = new int[keyTime.length];
        for (int i = 0; i < keyTime.length; i++) {
            minutes[i] = Integer.parseInt(keyTime[i].substring(0, 2)) * 60 + Integer.parseInt(keyTime[i].substring(3, 5));
        }
        Set<String> alerted = new TreeSet<>();
        for (int i = 0; i < keyName.length; i++) {
            List<Integer> inside = new ArrayList<>();
            for (int j = 0; j < keyName.length; j++) {
                int later = minutes[j] - minutes[i];
                if (keyName[j].equals(keyName[i]) && later >= 0 && later <= 60) inside.add(j);
            }
            if (inside.size() >= 3) alerted.add(keyName[i]);
        }
        return new ArrayList<>(alerted);
    }
}
