function classifyCharacterCase(ch) {
    if (ch >= 'A' && ch <= 'Z') return 1;
    if (ch >= 'a' && ch <= 'z') return 0;
    return -1;
}
