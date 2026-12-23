class Solution {
    public List<String> invalidTransactions(String[] transactions) {
        int n = transactions.length;
        String[] name = new String[n];
        int[] time = new int[n];
        int[] amount = new int[n];
        String[] city = new String[n];
        for (int i = 0; i < n; i++) {
            String[] parts = transactions[i].split(",");
            name[i] = parts[0];
            time[i] = Integer.parseInt(parts[1]);
            amount[i] = Integer.parseInt(parts[2]);
            city[i] = parts[3];
        }

        List<String> out = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            boolean bad = amount[i] > 1000;
            for (int j = 0; j < n; j++) {
                if (j == i) {
                    continue;
                }
                int gap = Math.abs(time[j] - time[i]);
                boolean clash = name[j].equals(name[i]) && !city[j].equals(city[i]) && gap <= 60;
                if (clash) {
                    bad = true;
                    break;
                }
            }
            if (bad) {
                out.add(transactions[i]);
            }
        }
        return out;
    }
}
