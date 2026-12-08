public final class Split {
    private Split() {}

    /** The words of a line, in order. */
    public static List<String> wordsOf(String text) {
        List<String> out = new ArrayList<>();
        for (String w : text.split(" ")) {
            if (!w.isEmpty()) out.add(w);
        }
        return out;
    }
}
