class Sampler {
public:
    Sampler() {}

    bool inRange(int count) {
        for (int i = 0; i < count; i++) {
            int r = rand7();
            if (r < 1 || r > 7) return false;
        }
        return true;
    }

    int distinct(int count) {
        set<int> seen;
        for (int i = 0; i < count; i++) seen.insert(rand7());
        return seen.size();
    }
};
