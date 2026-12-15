class Rack {
    private final String[] coats;

    Rack(int hooks) {
        coats = new String[hooks];
    }

    // The lowest free hook, or -1.
    int hang(String guest) {
        for (int hook = 0; hook < coats.length; hook++) {
            if (coats[hook] == null) {
                coats[hook] = guest;
                return hook;
            }
        }
        return -1;
    }

    String take(int hook) {
        if (!holds(hook)) return "";
        String guest = coats[hook];
        coats[hook] = null;
        return guest;
    }

    boolean holds(int hook) {
        return hook >= 0 && hook < coats.length && coats[hook] != null;
    }
}
