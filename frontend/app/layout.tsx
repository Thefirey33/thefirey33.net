import type { Metadata } from "next";
import "./globals.css";
import Logo from "@/app/favicon.ico";
import Image from "next/image";
import localFont from "next/font/local";
import Link from "next/link";
import BackgroundCanvasElement from "./components/BackgroundCanvasElement";

const nerdFont = localFont({
  src: [
    {
      path: "./font/AgaveNerdFont-Regular.ttf",
      style: "normal",
    },
    {
      path: "./font/AgaveNerdFontMono-Bold.ttf",
      style: "italic",
    },
  ],
});

export const metadata: Metadata = {
  metadataBase: new URL("https://thefirey33.net/"),
  title: "thefirey33",
  description: "Thefirey33's Portfolio!",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="en" className={`h-full antialiased ${nerdFont.className}`}>
      <body className="min-h-full flex flex-col vc-init">
        <BackgroundCanvasElement />
        <nav className="flex flex-row p-4 gap-3 bg-black/70 rounded-b-md w-full min-h-10 border-b-2 border-white">
          <Link
            href={"/"}
            aria-label="Logo"
            className="flex flex-row gap-4 w-max transition-all items-center text-center hover:bg-white hover:text-black p-2 rounded-md"
          >
            <Image src={Logo} alt="Logo" width={32} height={32} />
            <h1 className="not-md:hidden">Thefirey33</h1>
          </Link>
        </nav>
        {children}
      </body>
    </html>
  );
}
