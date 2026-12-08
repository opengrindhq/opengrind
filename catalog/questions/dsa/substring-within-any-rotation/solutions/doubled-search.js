function substringInRotation(s, t) {
    return t.length <= s.length && (s + s).includes(t);
}
