import java.util.Arrays;
import java.util.stream.Collectors;

public class ProcessNames {

    public String processNames(String[] names) {
        return Arrays.stream(names)
                .filter(name -> name.length() >= 3 && name.length() <= 4)
                .map(String::toUpperCase)
                .collect(Collectors.joining(" "));
    }

    public static void main(String[] args) {
        ProcessNames pn = new ProcessNames();
        String[] names = {"Susanna", "Joe", "Lu", "Timmy", "Rafael", "Lisa"};
        System.out.println(pn.processNames(names));
    }
}
