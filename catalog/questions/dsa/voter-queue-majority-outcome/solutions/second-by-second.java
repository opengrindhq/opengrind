class Solution {
    public String electionOutcome(String queue) {
        int n = queue.length();
        String aRow = queue.replace('B', '-'); // only the A supporters
        String bRow = queue.replace('A', '-'); // only the B supporters
        String[] outcome = queue.split("");
        List<Integer> waiting = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (queue.charAt(i) == '-') waiting.add(i);
        }
        int second = 0;
        while (!waiting.isEmpty() && second < n - 1) {
            second++;
            aRow = aRow.substring(1) + "-";        // every A supporter moves one place left
            bRow = "-" + bRow.substring(0, n - 1); // every B supporter moves one place right
            List<Integer> still = new ArrayList<>();
            for (int i : waiting) {
                boolean aHere = aRow.charAt(i) == 'A';
                boolean bHere = bRow.charAt(i) == 'B';
                if (aHere && bHere) outcome[i] = "tie";
                else if (aHere) outcome[i] = "A";
                else if (bHere) outcome[i] = "B";
                else still.add(i);
            }
            waiting = still;
        }
        int a = 0, b = 0;
        for (String result : outcome) {
            if (result.equals("A")) a++;
            else if (result.equals("B")) b++;
        }
        if (a > b) return "A";
        if (b > a) return "B";
        return "TIE";
    }
}
