import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Each rule turns an amount and some people into whole-cent shares, or returns null when the request does not add up. */
class Splits {
    private static boolean peopleOk(String payer, long amount, List<String> people) {
        if (payer.isEmpty() || amount <= 0 || people.isEmpty()) return false;
        for (String p : people) if (p.isEmpty()) return false;
        return new HashSet<>(people).size() == people.size();
    }

    static Map<String, Long> equal(String payer, long amount, List<String> people) {
        if (!peopleOk(payer, amount, people)) return null;
        long base = amount / people.size();
        long extra = amount % people.size();
        Map<String, Long> out = new LinkedHashMap<>();
        for (int i = 0; i < people.size(); i++) out.put(people.get(i), base + (i < extra ? 1 : 0));
        return out;
    }

    static Map<String, Long> exact(String payer, long amount, List<String> people, List<Long> shares) {
        if (!peopleOk(payer, amount, people)) return null;
        if (shares.size() != people.size()) return null;
        long sum = 0;
        for (long s : shares) {
            if (s < 0) return null;
            sum += s;
        }
        if (sum != amount) return null;
        Map<String, Long> out = new LinkedHashMap<>();
        for (int i = 0; i < people.size(); i++) out.put(people.get(i), shares.get(i));
        return out;
    }

    static Map<String, Long> percent(String payer, long amount, List<String> people, List<Integer> percents) {
        if (!peopleOk(payer, amount, people)) return null;
        if (percents.size() != people.size()) return null;
        int total = 0;
        for (int p : percents) {
            if (p < 0) return null;
            total += p;
        }
        if (total != 100) return null;
        long[] shares = new long[people.size()];
        long given = 0;
        for (int i = 0; i < shares.length; i++) {
            shares[i] = amount * percents.get(i) / 100;
            given += shares[i];
        }
        long left = amount - given;
        for (int i = 0; i < shares.length && left > 0; i++) {
            if (percents.get(i) > 0) {
                shares[i]++;
                left--;
            }
        }
        Map<String, Long> out = new LinkedHashMap<>();
        for (int i = 0; i < shares.length; i++) out.put(people.get(i), shares[i]);
        return out;
    }
}
