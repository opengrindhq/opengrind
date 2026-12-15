class CoatCheck {
    private final Rack rack;
    private final FeeRule fee = new FlatFee();

    CoatCheck(int hooks) {
        rack = new Rack(hooks);
    }

    public int leave(String guest) {
        return rack.hang(guest);
    }

    public String collect(int hook) {
        return rack.take(hook);
    }

    public int bill(int hook) {
        return rack.holds(hook) ? fee.of(hook) : 0;
    }
}
