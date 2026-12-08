/** Turns any spelling of a URL into one plain form, and reads its host and path. */
class UrlRules {
    static final String MARK = "//";

    static String normalize(String text) {
        if (text == null || text.isEmpty()) return "";
        for (int i = 0; i < text.length(); i++) {
            if (text.charAt(i) <= ' ') return "";
        }
        if (!text.startsWith(MARK)) return "";
        String rest = text.substring(MARK.length());
        int cut = rest.indexOf('#');
        if (cut >= 0) rest = rest.substring(0, cut);
        int end = rest.length();
        for (int i = 0; i < rest.length(); i++) {
            char ch = rest.charAt(i);
            if (ch == '/' || ch == '?') {
                end = i;
                break;
            }
        }
        String authority = rest.substring(0, end).toLowerCase();
        String tail = rest.substring(end);
        int colon = authority.indexOf(':');
        String host = colon < 0 ? authority : authority.substring(0, colon);
        if (host.isEmpty()) return "";
        if (colon >= 0) {
            String port = authority.substring(colon + 1);
            if (port.isEmpty()) return "";
            for (int i = 0; i < port.length(); i++) {
                if (port.charAt(i) < '0' || port.charAt(i) > '9') return "";
            }
        }
        int queryAt = tail.indexOf('?');
        String path = queryAt < 0 ? tail : tail.substring(0, queryAt);
        String query = queryAt < 0 ? "" : tail.substring(queryAt);
        while (path.length() > 1 && path.endsWith("/")) path = path.substring(0, path.length() - 1);
        if (path.isEmpty()) path = "/";
        if (query.equals("?")) query = "";
        return MARK + authority + path + query;
    }

    static String host(String url) {
        if (url.isEmpty()) return "";
        String rest = url.substring(MARK.length());
        String authority = rest.substring(0, rest.indexOf('/'));
        int colon = authority.indexOf(':');
        return colon < 0 ? authority : authority.substring(0, colon);
    }

    static String path(String url) {
        String rest = url.substring(MARK.length());
        String tail = rest.substring(rest.indexOf('/'));
        int queryAt = tail.indexOf('?');
        return queryAt < 0 ? tail : tail.substring(0, queryAt);
    }
}
