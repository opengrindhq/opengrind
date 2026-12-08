class Solution {
    public int[] filterNewContacts(String[] oldNames, String[] oldPhones, String[] newNames, String[] newPhones) {
        Set<String> names = new HashSet<>(Arrays.asList(oldNames));
        Set<String> phones = new HashSet<>(Arrays.asList(oldPhones));
        List<Integer> keep = new ArrayList<>();
        for (int i = 0; i < newNames.length; i++) {
            if (!names.contains(newNames[i]) && !phones.contains(newPhones[i])) keep.add(i);
        }
        int[] out = new int[keep.size()];
        for (int i = 0; i < out.length; i++) out[i] = keep.get(i);
        return out;
    }
}
