function capitalOf(states, capitals, state) {
    const lookup = new Map();
    for (let i = 0; i < states.length; i++) {
        lookup.set(states[i], capitals[i]);
    }
    return lookup.get(state);
}
