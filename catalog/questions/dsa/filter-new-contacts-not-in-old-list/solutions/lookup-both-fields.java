class Solution {
    public int[] filterNewContacts(String[] oldNames, String[] oldPhones, String[] newNames, String[] newPhones) {
        Set<String> seenNames = new HashSet<>();
        Set<String> seenPhones = new HashSet<>();
        for (int j = 0; j < oldNames.length; j++) {
            seenNames.add(oldNames[j]);
            seenPhones.add(oldPhones[j]);
        }
        List<Integer> keep = new ArrayList<>();
        for (int i = 0; i < newNames.length; i++) {
            boolean nameSeen = seenNames.contains(newNames[i]);
            boolean phoneSeen = seenPhones.contains(newPhones[i]);
            if (!nameSeen && !phoneSeen) keep.add(i);
        }
        int[] out = new int[keep.size()];
        for (int k = 0; k < out.length; k++) out[k] = keep.get(k);
        return out;
    }
}
