class DataStream {
    int value;
    int k;
    vector<int> stream;

public:
    DataStream(int value, int k) : value(value), k(k) {}

    bool consec(int num) {
        stream.push_back(num);
        int start = (int)stream.size() - k;  // where the last k numbers begin
        if (start < 0) return false;
        for (int i = start; i < (int)stream.size(); i++) {
            if (stream[i] != value) return false;
        }
        return true;
    }
};
