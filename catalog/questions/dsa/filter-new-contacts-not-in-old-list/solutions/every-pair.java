class Solution {
    public int[] filterNewContacts(String[] oldNames, String[] oldPhones, String[] newNames, String[] newPhones) {
        List<Integer> keep = new ArrayList<>();
        for (int i = 0; i < newNames.length; i++) {
            boolean clash = false;
            for (int j = 0; j < oldNames.length; j++) {
                if (newNames[i].equals(oldNames[j]) || newPhones[i].equals(oldPhones[j])) {
                    clash = true;
                    break;
                }
            }
            if (!clash) keep.add(i);
        }
        int[] out = new int[keep.size()];
        for (int k = 0; k < out.length; k++) out[k] = keep.get(k);
        return out;
    }
}
