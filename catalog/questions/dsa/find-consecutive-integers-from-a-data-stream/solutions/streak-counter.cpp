class DataStream {
    int value;
    int k;
    // How many numbers in a row, ending with the newest, equal value.
    int run = 0;

public:
    DataStream(int value, int k) : value(value), k(k) {}

    bool consec(int num) {
        run = num == value ? run + 1 : 0;
        return run >= k;
    }
};
