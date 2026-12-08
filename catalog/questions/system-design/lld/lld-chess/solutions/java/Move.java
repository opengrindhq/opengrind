/** From one square to another. kind is empty for an ordinary move, or castle or en-passant. */
record Move(int origin, int target, String kind) {
    Move(int origin, int target) {
        this(origin, target, "");
    }
}
